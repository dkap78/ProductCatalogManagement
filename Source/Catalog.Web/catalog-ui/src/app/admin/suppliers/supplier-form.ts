import {
  ChangeDetectionStrategy,
  Component,
  inject
} from '@angular/core';

import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';

@Component({
  selector: 'supplier-form',
  imports: [
    ReactiveFormsModule,
    MatInputModule,
    MatButtonModule
  ],
  templateUrl: './supplier-form.html',
  styleUrl: './supplier-form.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class SupplierFormComponent {

  private fb = inject(FormBuilder);

  readonly form = this.fb.nonNullable.group({
    name: ['', Validators.required],
    email: ['', Validators.email]
  });

}