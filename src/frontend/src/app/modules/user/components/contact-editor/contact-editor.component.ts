import {
  Component,
  DestroyRef,
  EventEmitter,
  Input,
  OnChanges,
  Output,
  inject,
  signal,
} from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { UserApiService } from '../../services/user-api.service';
import type { CityResponse, CountryResponse, StateResponse } from '../../models/user.models';
import type { ContactsValue } from '../../models/contacts-value';
import { requestError } from '@app/core/http/request-error';
@Component({
  selector: 'app-contact-editor',
  imports: [
    ReactiveFormsModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
  ],
  templateUrl: './contact-editor.component.html',
  styleUrl: './contact-editor.component.scss',
})
export class ContactEditorComponent implements OnChanges {
  @Input() value: ContactsValue = { addresses: [], phones: [] };
  @Input() required = false;
  @Output() readonly valueChange = new EventEmitter<ContactsValue>();
  private readonly fb = inject(FormBuilder).nonNullable;
  private readonly api = inject(UserApiService);
  private readonly destroyRef = inject(DestroyRef);
  readonly countries = signal<CountryResponse[]>([]);
  readonly states = signal<StateResponse[][]>([]);
  readonly cities = signal<CityResponse[][]>([]);
  readonly error = signal('');
  private lastEmitted = '';
  readonly form = this.fb.group({
    addresses: this.fb.array([this.addressGroup()]),
    phones: this.fb.array([this.phoneGroup()]),
  });
  constructor() {
    this.api
      .countries()
      .pipe(takeUntilDestroyed())
      .subscribe({
        next: (data) => this.countries.set(data),
        error: (error: unknown) => this.error.set(requestError(error)),
      });
    this.form.valueChanges.pipe(takeUntilDestroyed()).subscribe(() => this.emit());
  }
  private addressGroup() {
    return this.fb.group({
      countryId: [0],
      stateId: [0],
      cityId: [0, Validators.min(1)],
      street: ['', Validators.required],
      number: ['', Validators.required],
      additionalInfo: [''],
      neighborhood: ['', Validators.required],
      postalCode: ['', Validators.required],
      latitude: this.fb.control<number | null>(null),
      longitude: this.fb.control<number | null>(null),
      description: [''],
    });
  }
  private phoneGroup() {
    return this.fb.group({
      number: ['', Validators.required],
      type: [1, Validators.min(1)],
      description: [''],
    });
  }
  ngOnChanges(): void {
    if (JSON.stringify(this.value) === this.lastEmitted) {
      return;
    }
    this.form.controls.addresses.clear({ emitEvent: false });
    this.form.controls.phones.clear({ emitEvent: false });
    for (const address of this.value.addresses) {
      const group = this.addressGroup();
      group.patchValue({
        ...address,
        additionalInfo: address.additionalInfo ?? '',
        description: address.description ?? '',
        latitude: address.latitude ?? null,
        longitude: address.longitude ?? null,
      });
      this.form.controls.addresses.push(group, { emitEvent: false });
    }
    for (const phone of this.value.phones) {
      const group = this.phoneGroup();
      group.patchValue({ ...phone, description: phone.description ?? '' });
      this.form.controls.phones.push(group, { emitEvent: false });
    }
    this.states.set([]);
    this.cities.set([]);
  }
  addAddress(): void {
    this.form.controls.addresses.push(this.addressGroup());
  }
  removeAddress(index: number): void {
    this.form.controls.addresses.removeAt(index);
    this.states.update((rows) => rows.filter((_, i) => i !== index));
    this.cities.update((rows) => rows.filter((_, i) => i !== index));
  }
  addPhone(): void {
    this.form.controls.phones.push(this.phoneGroup());
  }
  removePhone(index: number): void {
    this.form.controls.phones.removeAt(index);
  }
  loadStates(index: number, countryId: number): void {
    this.form.controls.addresses.at(index).patchValue({ stateId: 0, cityId: 0 });
    this.api
      .states(countryId)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (data) =>
          this.states.update((rows) => {
            const next = [...rows];
            next[index] = data;
            return next;
          }),
        error: (error: unknown) => this.error.set(requestError(error)),
      });
  }
  loadCities(index: number, stateId: number): void {
    this.form.controls.addresses.at(index).patchValue({ cityId: 0 });
    this.api
      .cities(stateId)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (data) =>
          this.cities.update((rows) => {
            const next = [...rows];
            next[index] = data;
            return next;
          }),
        error: (error: unknown) => this.error.set(requestError(error)),
      });
  }
  validate(): boolean {
    this.form.markAllAsTouched();
    return (
      this.form.valid &&
      (!this.required ||
        (this.form.controls.addresses.length > 0 && this.form.controls.phones.length > 0))
    );
  }
  private emit(): void {
    const raw = this.form.getRawValue();
    const contacts: ContactsValue = {
      addresses: raw.addresses.map(({ countryId, stateId, ...address }) => address),
      phones: raw.phones,
    };
    this.lastEmitted = JSON.stringify(contacts);
    this.valueChange.emit(contacts);
  }
}
