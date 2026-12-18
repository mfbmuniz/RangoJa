import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { AUTHENTICATION_ENDPOINTS as endpoints } from '../../../configs/endpoints/authentication.endpoints';
import type {
  LoginRequest,
  LoginResponse,
  ForgotPasswordRequest,
  ResetPasswordRequest,
} from '../models/authentication.models';
import type { CreateUserRequest, UserResponse } from '../../user/models/user.models';
@Injectable({ providedIn: 'root' })
export class AuthenticationApiService {
  private readonly http = inject(HttpClient);
  login(request: LoginRequest) {
    return this.http.post<LoginResponse>(endpoints.login, request);
  }
  register(request: CreateUserRequest) {
    return this.http.post<UserResponse>(endpoints.register, request);
  }
  forgotPassword(request: ForgotPasswordRequest) {
    return this.http.post<{ message: string }>(endpoints.forgotPassword, request);
  }
  resetPassword(request: ResetPasswordRequest) {
    return this.http.post<{ message: string }>(endpoints.resetPassword, request);
  }
}
