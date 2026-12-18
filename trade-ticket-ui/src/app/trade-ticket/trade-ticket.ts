import { Component, signal, inject } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Api } from '../services/api';

@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-trade-ticket',
  styleUrl: './trade-ticket.css',
  templateUrl: './trade-ticket.html',
})

export class TradeTicket {
  private api = inject(Api);
  form = new FormGroup({
    symbol: new FormControl('AAPL', { nonNullable: true }),
    side: new FormControl<'Buy' | 'Sell'>('Buy', { nonNullable: true }),
    quantity: new FormControl(1, { nonNullable: true, validators: [Validators.required, Validators.min(1)] })
  });

  submitting = signal(false);
  message = signal('');
  error = signal('');

  private idempotencyKey = crypto.randomUUID();

  submit() {
    if (this.form.invalid) {
      this.error.set('Please fill out all required fields.');
      return;
    }

    this.submitting.set(true);
    this.message.set('');
    this.error.set('');

    this.api.placeOrder(this.form.getRawValue(),this.idempotencyKey).subscribe({next:(order) => {
      this.message.set(`Order placed, ${order.side === 'Buy' ? 'Bought' : 'Sold'} ${order.quantity} shares of ${order.symbol} at $${order.price}`)
      this.idempotencyKey = crypto.randomUUID()
      this.submitting.set(false)
    }, error:(err) => {
      this.error.set(err.error?.error ?? 'Order failed')
      this.submitting.set(false)
    }})
  }
}
