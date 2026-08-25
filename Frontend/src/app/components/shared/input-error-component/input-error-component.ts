import { Component, input } from '@angular/core';

@Component({
  selector: 'app-input-error-component',
  imports: [],
  templateUrl: './input-error-component.html',
  styleUrl: './input-error-component.scss',
})
export class InputErrorComponent {
  readonly errorMessage = input('');
}
