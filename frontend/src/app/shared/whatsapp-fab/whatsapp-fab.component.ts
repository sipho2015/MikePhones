import { Component } from '@angular/core';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-whatsapp-fab',
  standalone: true,
  templateUrl: './whatsapp-fab.component.html',
  styleUrl: './whatsapp-fab.component.scss'
})
export class WhatsAppFabComponent {
  protected readonly whatsappUrl = `https://wa.me/${environment.whatsappNumber.replace(/[^0-9]/g, '')}`;
}