import {
  ChangeDetectionStrategy,
  Component
} from '@angular/core';

@Component({
  selector: 'payment-history',
  templateUrl: './payment-history.html',
  styleUrl: './payment-history.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class PaymentHistoryComponent {}