import './globals.css';

export const metadata = {
  title: 'CMDB — управление инфраструктурой',
  description: 'Единое пространство для управления IT-активами',
};

export default function RootLayout({ children }) {
  return <html lang="ru"><body>{children}</body></html>;
}
