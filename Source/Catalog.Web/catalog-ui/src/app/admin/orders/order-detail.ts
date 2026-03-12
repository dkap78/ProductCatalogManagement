import {
  ChangeDetectionStrategy,
  Component
} from '@angular/core';

@Component({
  selector: 'order-detail',
  templateUrl: './order-detail.html',
  styleUrl: './order-detail.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class OrderDetailComponent {}