import os
import random
import uuid
from locust import HttpUser, between, task
from locust.exception import StopUser

RESOURCES = ['companies', 'models', 'statuses', 'types', 'employees', 'locations',
             'manufacturers', 'operating-systems', 'roles', 'software', 'users']
IMPORTS = ['manufacturers', 'models', 'device-software', 'operating-systems',
           'software', 'locations', 'employees', 'types', 'devices']

class CmdbUser(HttpUser):
    wait_time = between(1, 3)

    def on_start(self):
        email = os.getenv('LOCUST_EMAIL', 'admin@m.ru')
        password = os.getenv('LOCUST_PASSWORD')
        if not password:
            print('Set LOCUST_PASSWORD to an existing administrator password')
            raise StopUser()
        response = self.client.post('/api/v1/auth/login', json={'email': email, 'password': password}, name='POST /api/v1/auth/login')
        if response.status_code != 200:
            raise StopUser()
        self.client.headers.update({'Authorization': 'Bearer ' + response.json()['token']})

    @task(5)
    def read_catalog(self):
        resource = random.choice(RESOURCES)
        path = '/api/v1/' + resource
        response = self.client.get(path, name='GET ' + path)
        if response.status_code == 200:
            rows = response.json()
            if isinstance(rows, list) and rows:
                self.client.get(path + '/' + str(random.choice(rows)['id']), name='GET ' + path + '/{id}')

    @task(2)
    def read_views(self):
        self.client.get('/api/v1/device-view-fields')
        response = self.client.get('/api/v1/device-views')
        if response.status_code == 200 and response.json():
            view_id = random.choice(response.json())['id']
            self.client.get(f'/api/v1/device-views/{view_id}', name='GET /api/v1/device-views/{id}')

    @task(1)
    def device_list(self):
        self.client.get('/api/v1/devices', timeout=120)

    @task(1)
    def create_type(self):
        path = '/api/v1/types'
        data = {'name': 'locust-' + uuid.uuid4().hex}
        response = self.client.post(path, json=data)
        if response.status_code == 201:
            item_id = response.json()['id']
            try:
                self.client.get(f'{path}/{item_id}', name='GET /api/v1/types/{id}')
                self.client.put(f'{path}/{item_id}', json={'id': item_id, **data}, name='PUT /api/v1/types/{id}')
            finally:
                self.client.delete(f'{path}/{item_id}', name='DELETE /api/v1/types/{id}')

    @task(1)
    def import_validation(self):
        path = '/api/v1/' + random.choice(IMPORTS) + '/import'
        with self.client.post(path, files={'file': ('empty.csv', b'', 'text/csv')}, name='POST ' + path + ' [empty validation]', catch_response=True) as response:
            if response.status_code != 400:
                response.failure(f'Expected 400, got {response.status_code}')
            else:
                response.success()
