import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PaymentEntry } from './payment-entry';

describe('PaymentEntry', () => {
  let component: PaymentEntry;
  let fixture: ComponentFixture<PaymentEntry>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PaymentEntry],
    }).compileComponents();

    fixture = TestBed.createComponent(PaymentEntry);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
