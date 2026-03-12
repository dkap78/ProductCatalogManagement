import { TestBed } from '@angular/core/testing';
import { ViewToggleComponent } from './view-toggle';

describe('ViewToggleComponent', () => {

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ViewToggleComponent]
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(ViewToggleComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });

});