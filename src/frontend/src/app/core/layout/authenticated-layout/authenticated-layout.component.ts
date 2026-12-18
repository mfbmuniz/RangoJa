import { Component, inject, signal, computed } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatButtonModule } from '@angular/material/button';
import { SessionService } from '../../security/session.service';
import { NAVIGATION } from '@app/configs/constants/navigation';
@Component({
  selector: 'app-authenticated-layout',
  imports: [RouterLink, RouterLinkActive, RouterOutlet, MatSidenavModule, MatButtonModule],
  templateUrl: './authenticated-layout.component.html',
  styleUrl: './authenticated-layout.component.scss',
})
export class AuthenticatedLayoutComponent {
  readonly session = inject(SessionService);
  readonly menuOpen = signal(false);
  readonly navigation = computed(() =>
    NAVIGATION.filter((item) => !item.roles || this.session.hasRole(...item.roles)),
  );
}
