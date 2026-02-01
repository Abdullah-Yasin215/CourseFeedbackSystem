import { Component, Injector, OnInit, ChangeDetectionStrategy, ChangeDetectorRef, AfterViewInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AppComponentBase } from '@shared/app-component-base';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import { FeedbackServiceProxy } from '@shared/services/feedback.service';
import { SharedModule } from '@shared/shared.module';

@Component({
    templateUrl: './home.component.html',
    animations: [appModuleAnimation()],
    changeDetection: ChangeDetectionStrategy.OnPush,
    standalone: true,
    imports: [SharedModule, CommonModule]
})
export class HomeComponent extends AppComponentBase implements OnInit, AfterViewInit {
    stats: any = { totalFeedbacks: 0, topCourses: [] };
    loading = false;

    constructor(
        injector: Injector,
        private _feedbackService: FeedbackServiceProxy,
        private _cdr: ChangeDetectorRef
    ) {
        super(injector);
    }

    ngOnInit(): void {
        this.getStats();
    }

    ngAfterViewInit(): void {
        setTimeout(() => {
            this._cdr.markForCheck();
        }, 100);
    }

    getStats() {
        this.loading = true;
        this._feedbackService.getDashboardStats().subscribe(result => {
            this.stats = result.result; // Fix: Access inner result
            console.log('Dashboard Stats:', this.stats);
            this.loading = false;
            this._cdr.markForCheck();
        },
            (err) => {
                this.loading = false;
                this._cdr.markForCheck();
            });
    }
}
