import { Component } from '@angular/core';
import { BicycleService } from '../bicycle-service';
import { Bicycle } from '../bicycle.model';

@Component({
  selector: 'app-bicycle-view',
  standalone: true,
  templateUrl: './bicycle-view.html',
  styleUrl: './bicycle-view.scss',
})
export class BicycleViewComponent {
data: Bicycle[] = [];
constructor(private apiService: BicycleService) {}

  ngOnInit(): void {
    this.apiService.getData().subscribe({
      next: (response) => {this.data = response; console.log(this.data);},
      error: (err) => console.error(err)
    });
  }

}
