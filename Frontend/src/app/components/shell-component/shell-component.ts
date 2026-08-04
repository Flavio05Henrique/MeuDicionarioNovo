import { Component, signal } from '@angular/core';
import { MenuComponent } from './menu-component/menu-component';
import { RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-shell-component',
  standalone: true, 
  imports: [ MenuComponent, RouterOutlet ],
  templateUrl: './shell-component.html',
  styleUrl: './shell-component.scss',
})
export class ShellComponent {
}
