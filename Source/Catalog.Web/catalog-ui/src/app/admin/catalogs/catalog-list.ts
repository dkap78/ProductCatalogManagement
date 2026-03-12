import {
  ChangeDetectionStrategy,
  Component,
  inject,
  signal
} from '@angular/core';

import { CatalogService, Catalog } from './catalog.service';

@Component({
  selector: 'catalog-list',
  templateUrl: './catalog-list.html',
  styleUrl: './catalog-list.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class CatalogListComponent {

  private service = inject(CatalogService);

  readonly catalogs = signal<Catalog[]>([]);

  load() {
    this.service.list()
      .subscribe(c => this.catalogs.set(c));
  }

}