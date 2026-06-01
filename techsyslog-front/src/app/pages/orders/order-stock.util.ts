import { Product } from '../../core/models/app.models';

/** Produto pode ser adicionado a um pedido (apenas ativos). */
export function isProductAvailableForOrder(product: Product): boolean {
  return product.status === 'Active';
}

/** Quantidade máxima total do produto no carrinho. */
export function maxCartTotal(stock: number, inCart: number, orderReserved: boolean): number {
  return orderReserved ? stock + inCart : stock;
}

/** Quantidade que ainda pode ser adicionada ao carrinho. */
export function remainingToAdd(stock: number, inCart: number, orderReserved: boolean): number {
  return Math.max(0, maxCartTotal(stock, inCart, orderReserved) - inCart);
}
