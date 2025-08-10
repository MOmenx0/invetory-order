import { Environment } from '@abp/ng.core';

const baseUrl = 'http://localhost:4200';

export const environment = {
  production: false,
  application: {
    baseUrl: 'http://localhost:4200/',
    name: 'test2',
    logoUrl: '',
  },
  oAuthConfig: {
    issuer: 'https://localhost:44322/',
    redirectUri: baseUrl,
    clientId: 'test2_App',
    responseType: 'code',
    scope: 'offline_access test2',
    requireHttps: true
  },
  apis: {
    default: {
      url: 'https://localhost:44322',
      rootNamespace: 'test2',
    },
    test2: {
      url: 'https://localhost:44327',
      rootNamespace: 'test2',
    },
  },
} as Environment;
