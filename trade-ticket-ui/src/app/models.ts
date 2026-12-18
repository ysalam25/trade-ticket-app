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