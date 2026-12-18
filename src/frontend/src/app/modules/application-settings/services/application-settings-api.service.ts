import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { SETTINGS_ENDPOINT } from '@app/configs/endpoints/application-settings.endpoints';
import type {
  GlobalConfigurationResponse,
  UpdateGlobalConfigurationRequest,
} from '../models/application-settings.models';
@Injectable({ providedIn: 'root' })
export class ApplicationSettingsApiService {
  private readonly http = inject(HttpClient);
  get() {
    return this.http.get<GlobalConfigurationResponse>(SETTINGS_ENDPOINT);
  }
  update(request: UpdateGlobalConfigurationRequest) {
    return this.http.put<GlobalConfigurationResponse>(SETTINGS_ENDPOINT, request);
  }
}
