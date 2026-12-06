import { Component } from '@angular/core';

import { Header } from './components/header/header';
import { Navbar } from './components/navbar/navbar';
import { Home } from './components/home/home';

@Component({
  selector: 'app-root',
  imports: [Header, Navbar, Home],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
}