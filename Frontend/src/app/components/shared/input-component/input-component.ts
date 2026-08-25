import { CommonModule, NgComponentOutlet } from '@angular/common';
import { Component, computed, forwardRef, input, signal } from '@angular/core';
import { ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';
import { Control } from 'child_process';
import { BookOpenText, LucideAngularModule, Search, X } from 'lucide-angular';

const typesPart3 = ['number', 'password', 'email', 'search'];
const isClearValid = ['number', 'password', 'email', 'search']

@Component({
  selector: 'app-input-component',
  imports: [
    CommonModule,
    LucideAngularModule,
    
  ],
  templateUrl: './input-component.html',
  styleUrl: './input-component.scss',
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => InputComponent),
      multi: true
    }
  ]
})
export class InputComponent implements ControlValueAccessor {
  readonly label = input<string>('');
  readonly placeholder = input<string>('');
  readonly type = input<'text' | 'number' | 'password' | 'email' | 'search' | 'text-area'>('text');
  readonly isDisabled = input<boolean>(false);
  protected isClear = computed(() => {
    return isClearValid.includes(this.type());
  });
  protected fieldParts = computed(() => {
    return typesPart3.includes(this.type()) ? 'part-3' : 'part-1';
  });
  
  value = signal<string>('');
  readonly hasValue = computed(() => this.value().trim().length > 0);

  //icons
  search = Search;
  x = X;

  private onChange: (value: string) => void = () => {};
  private onTouched: () => void = () => {};

  
  writeValue(val: string): void {
    this.value.set(val || '');
  }

  registerOnChange(fn: (value: string) => void): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: () => void): void {
    this.onTouched = fn;
  }

  onInput(event: Event): void {
    const inputElement = event.target as HTMLInputElement;
    const newValue = inputElement.value;

    this.value.set(newValue);
    this.onChange(newValue);
  }

  onBlur(): void {
    this.onTouched();
  }
}
