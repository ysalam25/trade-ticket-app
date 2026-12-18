export interface Stock {
  id: number;
  symbol: string;
  name: string;
  price: number;
}

export interface PlaceOrderRequest {
  symbol: string;
  side: 'Buy' | 'Sell';
  quantity: number;
}

export interface Order {
  id: number;
  symbol: string;
  side: 'Buy' | 'Sell';
  quantity: number;
  price: number;
  createdAt: string;
}

export interface HoldingDto {
  symbol: string;
  quantity: number;
  averageCost: number;
  currentPrice: number;
  marketValue: number;
  profitLoss: number;
}

export interface PortfolioDto {
  cash: number;
  holdings: HoldingDto[];
  totalValue: number;
}