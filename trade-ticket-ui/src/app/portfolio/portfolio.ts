import { Component, inject, signal } from '@angular/core';
import { Api } from '../services/api';
import { PortfolioDto, } from '../models';
import { CurrencyPipe } from '@angular/common';


@Component({
  imports: [CurrencyPipe ],
  selector: 'app-portfolio',
  styleUrl: './portfolio.css',
  templateUrl: './portfolio.html',
})
export class Portfolio {
  private api = inject(Api);

  portfolio = signal<PortfolioDto | null>(null);

  ngOnInit() {
    this.load();
  }

  load() {
    this.api.getPortfolio().subscribe(data => this.portfolio.set(data))
  }
}

