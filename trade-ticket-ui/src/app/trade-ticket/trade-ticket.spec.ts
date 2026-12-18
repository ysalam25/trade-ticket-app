import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TradeTicket } from './trade-ticket';

describe('TradeTicket', () => {
  let component: TradeTicket;
  let fixture: ComponentFixture<TradeTicket>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TradeTicket],
    }).compileComponents();

    fixture = TestBed.createComponent(TradeTicket);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
