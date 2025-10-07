import {
  Directive,
  ElementRef,
  EventEmitter,
  Input,
  OnDestroy,
  OnInit,
  Output,
} from '@angular/core';

@Directive({
  selector: '[almostVisible]',
  standalone: true,
})
export class AlmostVisibleDirective implements OnInit, OnDestroy {
  @Output() visibilityChange = new EventEmitter<boolean>();
  @Input() threshold = 0;
  @Input() rootMargin: `${string}px` = '200px';

  private observer: IntersectionObserver | null = null;

  constructor(private readonly element: ElementRef) {}

  ngOnInit() {
    this.observer = new IntersectionObserver(
      (entries) => {
        entries.forEach((entry) => {
          this.visibilityChange.emit(entry.isIntersecting);
        });
      },
      {
        threshold: this.threshold,
        rootMargin: this.rootMargin,
      }
    );

    this.observer.observe(this.element.nativeElement);
  }

  ngOnDestroy() {
    if (this.observer) {
      this.observer.disconnect();
      this.observer = null;
    }
  }
}
