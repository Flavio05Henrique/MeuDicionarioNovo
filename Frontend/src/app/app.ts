import { Component, signal } from '@angular/core';
import { ShellComponent } from './components/shell-component/shell-component';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [
    ShellComponent
  ],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App {
  protected readonly title = signal('Frontend');
}
