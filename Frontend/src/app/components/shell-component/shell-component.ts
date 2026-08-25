import { Component, signal } from '@angular/core';
import { MenuComponent } from './menu-component/menu-component';
import { RouterOutlet } from '@angular/router';
import { DialogHostComponent } from '../../dialogs/dialog-host-component/dialog-host-component';

@Component({
  selector: 'app-shell-component',
  standalone: true, 
  imports: [ 
    MenuComponent, 
    RouterOutlet,
    DialogHostComponent
   ],
  templateUrl: './shell-component.html',
  styleUrl: './shell-component.scss',
})
export class ShellComponent {
}
