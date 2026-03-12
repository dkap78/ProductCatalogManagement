import {
  ChangeDetectionStrategy,
  Component,
  inject,
  signal
} from '@angular/core';

import { LogService } from './log.service';

@Component({
  selector: 'system-logs',
  templateUrl: './system-logs.html',
  styleUrl: './system-logs.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class SystemLogsComponent {

  private service = inject(LogService);

  readonly logs = signal<any[]>([]);

}