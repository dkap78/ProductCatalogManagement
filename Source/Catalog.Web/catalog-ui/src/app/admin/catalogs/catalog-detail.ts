import {
  ChangeDetectionStrategy,
  Component
} from '@angular/core';

@Component({
  selector: 'catalog-detail',
  templateUrl: './catalog-detail.html',
  styleUrl: './catalog-detail.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class CatalogDetailComponent {}