
import { Component } from '@angular/core';

@Component({
  selector: 'app-footer',
  standalone: true,
  templateUrl: './footer.html',
  styleUrl: './footer.css'
})
export class FooterComponent {

  hospitalName = 'City Care Hospital';

  contactNumber = '+91 9876543210';

  email = 'citycare@gmail.com';

}
