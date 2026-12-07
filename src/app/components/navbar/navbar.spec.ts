import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';

import { Navbar } from './navbar';

describe('Navbar', () => {
  let component: Navbar;
  let fixture: ComponentFixture<Navbar>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Navbar],
      providers: [
        provideRouter([])
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(Navbar);
    component = fixture.componentInstance;

    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should display ShopEase brand', () => {
    expect(fixture.nativeElement.textContent).toContain('ShopEase');
  });

  it('should display Home navigation link', () => {
    expect(fixture.nativeElement.textContent).toContain('Home');
  });

  it('should display Manage Products link', () => {
    expect(fixture.nativeElement.textContent).toContain('Manage Products');
  });

  it('should display Manage Categories link', () => {
    expect(fixture.nativeElement.textContent).toContain('Manage Categories');
  });
});