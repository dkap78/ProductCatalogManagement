import {
  ChangeDetectionStrategy,
  Component,
  inject
} from '@angular/core';

import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { CustomerService } from './customer.service';

@Component({
  selector: 'customer-form',
  imports: [
    ReactiveFormsModule,
    MatInputModule,
    MatButtonModule
  ],
  templateUrl: './customer-form.html',
  styleUrl: './customer-form.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class CustomerFormComponent {

  private fb = inject(FormBuilder);
  private service = inject(CustomerService);

  readonly form = this.fb.nonNullable.group({
    name: ['', Validators.required],
    email: ['', Validators.email],
    phone: ['']
  });

  submit() {

    if (this.form.invalid) return;

    this.service.create(this.form.getRawValue())
      .subscribe();

  }

}