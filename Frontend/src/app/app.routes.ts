import { Routes } from '@angular/router';

export const routes: Routes = [
    {
        path: '',
        redirectTo: 'words',
        pathMatch: 'full'
    },
    {
        path: 'words',
        loadComponent: () => import('./components/words-component/words-component').then(m => m.WordsComponent)
    },
    {
        path: 'texts',
        loadComponent: () => import('./components/texts-component/texts-component').then(m => m.TextsComponent)
    },
    {
        path: 'tasks',
        loadComponent: () => import('./components/tasks-component/tasks-component').then(m => m.TasksComponent)
    },
    {
        path: 'not-found',
        loadComponent: () => import('./components/not-found-component/not-found-component').then(m => m.NotFoundComponent)
    },
    {
        path: '**',
        redirectTo: 'not-found'
    },
];
