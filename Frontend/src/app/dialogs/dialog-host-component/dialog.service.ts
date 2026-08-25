import { Injectable, signal, Type } from '@angular/core';

export interface DialogConfig<D = any> {
  title?: string;
  data?: D;
}

@Injectable({
  providedIn: 'root'
})
export class DialogService {
  readonly isOpen = signal<boolean>(false);
  readonly componentToRender = signal<Type<any> | null>(null);
  readonly config = signal<DialogConfig>({});

  open<T>(component: Type<T>, config?: DialogConfig): void {
    this.componentToRender.set(component);
    this.config.set(config || {});
    this.isOpen.set(true);
  }

  close(): void {
    this.isOpen.set(false);
    this.componentToRender.set(null);
  }
}