import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import {StockList} from './stock-list/stock-list';
import { TradeTicket } from './trade-ticket/trade-ticket';

@Component({
  imports: [StockList, TradeTicket],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('trade-ticket-ui');
}
