import { ComponentFixture, TestBed } from '@angular/core/testing';

import { BicycleView } from './bicycle-view';

describe('BicycleView', () => {
  let component: BicycleView;
  let fixture: ComponentFixture<BicycleView>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [BicycleView],
    }).compileComponents();

    fixture = TestBed.createComponent(BicycleView);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
