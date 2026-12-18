import { Component, inject, signal } from '@angular/core';
import { Api } from '../services/api';
import { Stock } from '../models';
import { CurrencyPipe } from '@angular/common';

@Component({
  imports: [CurrencyPipe],
  selector: 'app-stock-list',
  styleUrl: './stock-list.css',
  templateUrl: './stock-list.html',
})
export class StockList {
  private api = inject(Api);


  stocks = signal<Stock[]>([]);

  ngOnInit(){
    this.api.getStocks().subscribe(data => this.stocks.set(data))
  }
  
}
