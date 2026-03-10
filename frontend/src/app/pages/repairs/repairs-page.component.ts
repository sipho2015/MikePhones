import { CommonModule } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { StoreApiService } from '../../core/services/store-api.service';

@Component({
  selector: 'app-repairs-page',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './repairs-page.component.html',
  styleUrl: './repairs-page.component.scss'
})
export class RepairsPageComponent {
  private readonly fb = inject(FormBuilder);
  private readonly api = inject(StoreApiService);
  private readonly otherOption = 'Other';

  protected readonly submitting = signal(false);
  protected readonly submitted = signal(false);

  protected readonly repairServices = [
    'Screen replacement',
    'Battery replacement',
    'Charging port repair',
    'Water damage repair',
    'Software issues',
    'Camera repair',
    'Speaker repair',
    'Phone not turning on',
    'Phone diagnostics'
  ];

  protected readonly brandModelMap: Record<string, string[]> = {
    Samsung: ['Galaxy S24', 'Galaxy S25 Ultra', 'Galaxy A55'],
    Apple: ['iPhone 15', 'iPhone 16', 'iPhone 17 Pro'],
    Huawei: ['P60 Pro', 'Nova 12'],
    Xiaomi: ['Redmi Note 14', 'Xiaomi 15'],
    Tecno: ['Camon 30', 'Spark 20']
  };

  protected readonly models = signal<string[]>([]);

  protected readonly form = this.fb.nonNullable.group({
    customerName: ['', [Validators.required, Validators.maxLength(140)]],
    customerPhone: ['', [Validators.required, Validators.maxLength(40)]],
    customerEmail: ['', [Validators.required, Validators.email]],
    phoneBrand: ['', Validators.required],
    phoneModel: ['', Validators.required],
    repairService: ['', Validators.required],
    otherPhoneBrand: ['', [Validators.maxLength(120)]],
    otherPhoneModel: ['', [Validators.maxLength(120)]],
    otherRepairService: ['', [Validators.maxLength(120)]],
    issueDescription: ['', [Validators.maxLength(1200)]],
    preferredDateUtc: ['']
  });

  protected onBrandChange(): void {
    const brand = this.form.controls.phoneBrand.value;
    if (brand === this.otherOption) {
      this.models.set([]);
      this.form.controls.phoneModel.setValue('');
    } else {
      this.models.set([...(this.brandModelMap[brand] ?? []), this.otherOption]);
      this.form.controls.phoneModel.setValue('');
      this.form.controls.otherPhoneBrand.setValue('');
    }

    this.updateBrandValidation();
    this.updateModelValidation();
  }

  protected onModelChange(): void {
    if (this.form.controls.phoneModel.value !== this.otherOption) {
      this.form.controls.otherPhoneModel.setValue('');
    }

    this.updateModelValidation();
  }

  protected onRepairServiceChange(): void {
    if (this.form.controls.repairService.value !== this.otherOption) {
      this.form.controls.otherRepairService.setValue('');
    }

    this.updateRepairServiceValidation();
  }

  protected isOtherBrandSelected(): boolean {
    return this.form.controls.phoneBrand.value === this.otherOption;
  }

  protected isOtherModelSelected(): boolean {
    return this.isOtherBrandSelected() || this.form.controls.phoneModel.value === this.otherOption;
  }

  protected isOtherServiceSelected(): boolean {
    return this.form.controls.repairService.value === this.otherOption;
  }

  protected getOtherOption(): string {
    return this.otherOption;
  }

  private updateBrandValidation(): void {
    const control = this.form.controls.otherPhoneBrand;
    if (this.isOtherBrandSelected()) {
      control.setValidators([Validators.required, Validators.maxLength(120)]);
    } else {
      control.setValidators([Validators.maxLength(120)]);
    }

    control.updateValueAndValidity({ emitEvent: false });
  }

  private updateModelValidation(): void {
    const phoneModelControl = this.form.controls.phoneModel;
    const otherModelControl = this.form.controls.otherPhoneModel;

    if (this.isOtherBrandSelected()) {
      phoneModelControl.clearValidators();
      otherModelControl.setValidators([Validators.required, Validators.maxLength(120)]);
    } else if (phoneModelControl.value === this.otherOption) {
      phoneModelControl.setValidators([Validators.required]);
      otherModelControl.setValidators([Validators.required, Validators.maxLength(120)]);
    } else {
      phoneModelControl.setValidators([Validators.required]);
      otherModelControl.setValidators([Validators.maxLength(120)]);
    }

    phoneModelControl.updateValueAndValidity({ emitEvent: false });
    otherModelControl.updateValueAndValidity({ emitEvent: false });
  }

  private updateRepairServiceValidation(): void {
    const control = this.form.controls.otherRepairService;
    if (this.isOtherServiceSelected()) {
      control.setValidators([Validators.required, Validators.maxLength(120)]);
    } else {
      control.setValidators([Validators.maxLength(120)]);
    }

    control.updateValueAndValidity({ emitEvent: false });
  }

  protected submit(): void {
    this.updateBrandValidation();
    this.updateModelValidation();
    this.updateRepairServiceValidation();

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const payload = this.form.getRawValue();
    const resolvedBrand = payload.phoneBrand === this.otherOption
      ? payload.otherPhoneBrand.trim()
      : payload.phoneBrand;

    const resolvedModel = this.isOtherModelSelected()
      ? payload.otherPhoneModel.trim()
      : payload.phoneModel;

    const resolvedRepairService = payload.repairService === this.otherOption
      ? payload.otherRepairService.trim()
      : payload.repairService;

    this.submitting.set(true);
    this.submitted.set(false);

    this.api.createRepairRequest({
      customerName: payload.customerName,
      customerPhone: payload.customerPhone,
      customerEmail: payload.customerEmail,
      phoneBrand: resolvedBrand,
      phoneModel: resolvedModel,
      repairService: resolvedRepairService,
      issueDescription: payload.issueDescription,
      preferredDateUtc: payload.preferredDateUtc || undefined
    }).subscribe({
      next: () => {
        this.submitting.set(false);
        this.submitted.set(true);
        this.form.reset({
          customerName: '',
          customerPhone: '',
          customerEmail: '',
          phoneBrand: '',
          phoneModel: '',
          repairService: '',
          otherPhoneBrand: '',
          otherPhoneModel: '',
          otherRepairService: '',
          issueDescription: '',
          preferredDateUtc: ''
        });
        this.models.set([]);
      },
      error: () => {
        this.submitting.set(false);
      }
    });
  }
}
