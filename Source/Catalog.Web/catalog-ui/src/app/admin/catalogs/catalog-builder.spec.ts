import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CatalogBuilder } from './catalog-builder';

describe('CatalogBuilder', () => {
  let component: CatalogBuilder;
  let fixture: ComponentFixture<CatalogBuilder>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CatalogBuilder],
    }).compileComponents();

    fixture = TestBed.createComponent(CatalogBuilder);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
