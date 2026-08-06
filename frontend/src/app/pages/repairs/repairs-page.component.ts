import { Component } from '@angular/core';

@Component({ selector: 'app-repairs-page', standalone: true, templateUrl: './repairs-page.component.html', styleUrl: './repairs-page.component.scss' })
export class RepairsPageComponent {
  protected readonly repairServices = ['Screen replacement', 'Battery replacement', 'Charging port repair', 'Water damage repair', 'Software issues', 'Camera repair', 'Speaker repair', 'Diagnostics'];
}
