import { environment } from '../../../environments/environment';
const base = `${environment.apiBaseUrl}/auth`;
export const AUTHENTICATION_ENDPOINTS = {
  login: `${base}/login`,
  register: `${base}/register`,
  forgotPassword: `${base}/forgot-password/email`,
  resetPassword: `${base}/reset-password`,
};
