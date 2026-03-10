import { Component, inject, signal } from '@angular/core';
import { FormArray, FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { StoreApiService } from '../../core/services/store-api.service';
import { PhoneSellRequest } from '../../models/store.models';

@Component({
  selector: 'app-sell-phone-page',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './sell-phone-page.component.html',
  styleUrl: './sell-phone-page.component.scss'
})
export class SellPhonePageComponent {
  private readonly fb = inject(FormBuilder);
  private readonly api = inject(StoreApiService);

  protected readonly submitting = signal(false);
  protected readonly submitted = signal(false);
  protected readonly imagePreviews = signal<string[]>([]);

  protected readonly form = this.fb.nonNullable.group({
    customerName: ['', [Validators.required, Validators.maxLength(140)]],
    customerPhone: ['', [Validators.required, Validators.maxLength(40)]],
    customerEmail: ['', [Validators.required, Validators.email]],
    phoneBrand: ['', [Validators.required, Validators.maxLength(120)]],
    phoneModel: ['', [Validators.required, Validators.maxLength(120)]],
    storageSize: ['', [Validators.required, Validators.maxLength(40)]],
    condition: ['Good', Validators.required],
    expectedPrice: [0, [Validators.required, Validators.min(1)]],
    additionalNotes: ['', [Validators.maxLength(1200)]],
    imageUrls: this.fb.array<string>([])
  });

  protected onFilesSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const files = input.files;

    if (!files?.length) {
      return;
    }

    const urlsControl = this.form.controls.imageUrls as FormArray;
    urlsControl.clear();
    this.imagePreviews.set([]);

    Array.from(files).slice(0, 5).forEach((file) => {
      const reader = new FileReader();
      reader.onload = () => {
        const result = typeof reader.result === 'string' ? reader.result : '';
        if (result) {
          urlsControl.push(this.fb.control(result, { nonNullable: true }));
          this.imagePreviews.set([...this.imagePreviews(), result]);
        }
      };

      reader.readAsDataURL(file);
    });
  }

  protected submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.submitting.set(true);
    this.submitted.set(false);

    const raw = this.form.getRawValue();
    const payload: PhoneSellRequest = {
      ...raw,
      condition: raw.condition as 'Excellent' | 'Good' | 'Fair' | 'Damaged',
      imageUrls: raw.imageUrls.filter((url): url is string => typeof url === 'string' && url.length > 0)
    };

    this.api.createSellPhoneRequest(payload).subscribe({
      next: () => {
        this.submitting.set(false);
        this.submitted.set(true);
        this.form.reset({ condition: 'Good', expectedPrice: 0 });
        (this.form.controls.imageUrls as FormArray).clear();
        this.imagePreviews.set([]);
      },
      error: () => this.submitting.set(false)
    });
  }
}
