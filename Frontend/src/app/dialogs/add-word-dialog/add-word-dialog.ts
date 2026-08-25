import { Component, inject } from '@angular/core';
import { InputComponent } from '../../components/shared/input-component/input-component';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { InputErrorComponent } from '../../components/shared/input-error-component/input-error-component';

@Component({
  selector: 'app-add-word-dialog',
  imports: [
    InputComponent,
    ReactiveFormsModule,
    InputErrorComponent
  ],
  templateUrl: './add-word-dialog.html',
  styleUrl: './add-word-dialog.scss',
})
export class AddWordDialog {
  private fb = inject(FormBuilder);

  readonly form = this.fb.group({
    word: ['', Validators.required],
    description: ['', Validators.required]
  })

  get word() {
    return this.form.controls.word;
  }

  get description() {
    return this.form.controls.description;
  }
}
