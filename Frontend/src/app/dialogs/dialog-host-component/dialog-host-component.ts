import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { DialogService } from './dialog.service';

@Component({
  selector: 'app-dialog-host-component',
  imports: [
    CommonModule
  ],
  templateUrl: './dialog-host-component.html',
  styleUrl: './dialog-host-component.scss',
})
export class DialogHostComponent {
  readonly dialog = inject(DialogService);
}
