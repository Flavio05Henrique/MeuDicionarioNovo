import { Component, inject } from '@angular/core';
import { InputComponent } from '../shared/input-component/input-component';
import { LucideAngularModule, PlusIcon } from 'lucide-angular';
import { DialogService } from '../../dialogs/dialog-host-component/dialog.service';
import { AddWordDialog } from '../../dialogs/add-word-dialog/add-word-dialog';

@Component({
  selector: 'app-words-component',
  imports: [
    InputComponent,
    LucideAngularModule
  ],
  templateUrl: './words-component.html',
  styleUrl: './words-component.scss',
})
export class WordsComponent {
  private dialog = inject(DialogService);

  //icons
  plus = PlusIcon;

  openAddWord(): void {
    this.dialog.open(AddWordDialog)
  }
}
