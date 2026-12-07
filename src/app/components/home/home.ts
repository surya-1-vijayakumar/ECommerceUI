import {
  Component,
  Input,
  Output,
  EventEmitter,
  OnInit,
  OnDestroy
} from '@angular/core';

@Component({
  selector: 'app-home',
  standalone: true,
  templateUrl: './home.html',
  styleUrl: './home.css'
})
export class Home implements OnInit, OnDestroy {

  title = 'Welcome to E-Commerce';
  message = 'Shop your favourite products!';

  @Input() productName = 'Laptop';

  @Output() productSelected = new EventEmitter<string>();

  ngOnInit(): void {
    console.log('Home component initialized');
  }

  changeMessage(): void {
    this.message = 'Thank you for visiting!';
  }

  selectProduct(): void {
    this.productSelected.emit(this.productName);
  }

  ngOnDestroy(): void {
    console.log('Home component destroyed');
  }
}