import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Output, output, signal, Signal } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { Sign } from 'crypto';
import { BookOpenText, FileText, ListTodo, LucideAngularModule, Menu, Moon, Sun } from 'lucide-angular';

@Component({
  selector: 'app-menu-component',
  imports: [
    CommonModule,
    RouterLink,
    RouterLinkActive,
    LucideAngularModule
  ],
  templateUrl: './menu-component.html',
  styleUrl: './menu-component.scss',
})
export class MenuComponent {
  
  isMenuOpen = signal(false);
  isDarkMode = signal(false);
  iconSize = 12;

  //Lucid icons
  fileText = FileText;
  sun = Sun;
  moon = Moon;
  menu = Menu;
  bookOpenText = BookOpenText;
  listToDo = ListTodo;

  toggleMenu(): void {
    this.isMenuOpen.update(e => !e);
  }

  closeMenu(): void {
    this.isMenuOpen.set(false);
  }

  openMenu(): void {
    this.isMenuOpen.set(true);
  }

  toggleDarkMode(): void {
    this.isDarkMode.update(e => !e);

    this.isDarkMode() 
      ? document.body.classList.add('dark-theme') 
      : document.body.classList.remove('dark-theme');
  }
}
