import { ComponentFixture, TestBed } from '@angular/core/testing';

import { BntToggleComponent } from './bnt-toggle-component';

describe('BntToggleComponent', () => {
  let component: BntToggleComponent;
  let fixture: ComponentFixture<BntToggleComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [BntToggleComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(BntToggleComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
