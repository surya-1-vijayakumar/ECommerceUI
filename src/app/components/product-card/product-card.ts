
import { Component, Input, Output, EventEmitter } from '@angular/core';

@Component({
  selector: 'app-product-card',
  standalone: true,
  templateUrl: './product-card.html',
  styleUrl: './product-card.css'
})
export class ProductCard {
  @Input() productName: string = 'Laptop';

  @Output() productSelected = new EventEmitter<string>();

  selectProduct(): void {
    this.productSelected.emit(this.productName);
  }
}
