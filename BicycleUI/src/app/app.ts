import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { BicycleViewComponent } from './bicycle-view/bicycle-view.component';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, BicycleViewComponent, CommonModule],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App {
  protected readonly title = signal('BicycleUI');
}
