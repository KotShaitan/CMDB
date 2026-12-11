const backend = process.env.API_INTERNAL_URL || 'http://localhost:8080';

/** @type {import('next').NextConfig} */
const config = {
  output: 'standalone',
  async rewrites() {
    return [{ source: '/api/:path*', destination: `${backend}/api/:path*` }];
  },
};
module.exports = config;
