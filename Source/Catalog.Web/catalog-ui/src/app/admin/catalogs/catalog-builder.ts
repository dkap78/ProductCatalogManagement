import {
  ChangeDetectionStrategy,
  Component,
  signal
} from '@angular/core';

import { ViewToggleComponent } from '../../../shared/components/card-list-toggle/view-toggle';

@Component({
  selector: 'catalog-builder',
  imports: [ViewToggleComponent],
  templateUrl: './catalog-builder.html',
  styleUrl: './catalog-builder.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class CatalogBuilderComponent {

  readonly viewMode = signal<'card' | 'list'>('card');

  setView(mode: 'card' | 'list') {
    this.viewMode.set(mode);
  }

}