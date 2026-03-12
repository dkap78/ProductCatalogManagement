import {
  ChangeDetectionStrategy,
  Component,
  inject
} from '@angular/core';

import { FormBuilder, ReactiveFormsModule } from '@angular/forms';

@Component({
  selector: 'payment-entry',
  imports: [ReactiveFormsModule],
  templateUrl: './payment-entry.html',
  styleUrl: './payment-entry.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class PaymentEntryComponent {

  private fb = inject(FormBuilder);

  readonly form = this.fb.group({
    amount: [],
    mode: []
  });

}