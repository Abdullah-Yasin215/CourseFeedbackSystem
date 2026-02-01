import { Component, Injector, OnInit, ViewChild, AfterViewInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AppComponentBase } from '@shared/app-component-base';
import { FeedbackServiceProxy } from '@shared/services/feedback.service';
import { CourseServiceProxy } from '@shared/services/course.service';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import { LazyLoadEvent, PrimeTemplate } from 'primeng/api';
import { Paginator } from 'primeng/paginator';
import { Table } from 'primeng/table';
import { finalize } from 'rxjs/operators';
import { AppConsts } from '@shared/AppConsts';

import { SharedModule } from '@shared/shared.module';

@Component({
    standalone: true,
    imports: [SharedModule, CommonModule, PrimeTemplate],
    templateUrl: './feedbacks.component.html',
    animations: [appModuleAnimation()]
})
export class FeedbacksComponent extends AppComponentBase implements OnInit, AfterViewInit {
    @ViewChild('dataTable', { static: true }) dataTable: Table;
    @ViewChild('paginator', { static: true }) paginator: Paginator;

    courses: any[] = [];

    // Create Dialog
    displayDialog = false;
    feedback: any = {};
    uploadUrl: string;
    uploadedFilePath: string;
    keyword = '';
    selectedCourseId: string | null = null;
    filterCourses: any[] = [];

    constructor(
        injector: Injector,
        private _feedbackService: FeedbackServiceProxy,
        private _courseService: CourseServiceProxy,
        private cd: ChangeDetectorRef
    ) {
        super(injector);
        this.uploadUrl = AppConsts.remoteServiceBaseUrl + '/api/Upload/UploadFile';
    }

    ngOnInit(): void {
        this.loadCourses();
    }

    ngAfterViewInit(): void {
        // Force initial data load after view is initialized
        setTimeout(() => {
            this.getFeedbacks();
        }, 100);
    }

    loadCourses() {
        this._courseService.getAll({ maxResultCount: 1000, skipCount: 0 }).subscribe(result => {
            this.courses = result.result.items.map(c => ({ label: c.courseName, value: c.id }));
            this.filterCourses = [{ label: this.l('All'), value: null }, ...this.courses];
            this.cd.markForCheck();
        });
    }

    getFeedbacks(event?: LazyLoadEvent) {
        if (event && this.primengTableHelper.shouldResetPaging(event)) {
            this.paginator.changePage(0);
        }

        this.primengTableHelper.showLoadingIndicator();

        const skipCount = this.primengTableHelper.getSkipCount(this.paginator, event) || 0;
        const maxResultCount = this.primengTableHelper.getMaxResultCount(this.paginator, event) || this.primengTableHelper.defaultRecordsCountPerPage;
        const sorting = this.primengTableHelper.getSorting(this.dataTable) || '';

        const params: any = {
            keyword: this.keyword,
            skipCount: skipCount,
            maxResultCount: maxResultCount,
            sorting: sorting
        };

        if (this.selectedCourseId) {
            params.courseId = this.selectedCourseId;
        }

        this._feedbackService.getAll(params).pipe(finalize(() => this.primengTableHelper.hideLoadingIndicator())).subscribe({
            next: (result) => {
                this.primengTableHelper.totalRecordsCount = result.result.totalCount;
                this.primengTableHelper.records = result.result.items;
                this.primengTableHelper.hideLoadingIndicator();
                this.cd.markForCheck();
            },
            error: (err) => {
                console.error('Error in getFeedbacks:', err);
                this.primengTableHelper.hideLoadingIndicator();
                this.cd.markForCheck();
            }
        });
    }

    showCreateDialog() {
        if (!this.permission.isGranted('Pages.Feedbacks.Create')) {
            this.notify.error(this.l('YouIsNotAuthorized'));
            return;
        }
        this.feedback = { rating: 5 };
        this.uploadedFilePath = null;
        this.displayDialog = true;
    }

    onUpload(event: any) {
        // Handle response
        const response = event.originalEvent.body;
        if (response && response.result) {
            this.uploadedFilePath = response.result.fileName;
            this.notify.success(this.l('FileUploaded'));
        }
    }

    save() {
        this.feedback.attachmentPath = this.uploadedFilePath ? this.uploadedFilePath : this.feedback.attachmentPath;

        if (this.feedback.id) {
            this._feedbackService.update(this.feedback).subscribe(() => {
                this.notify.success(this.l('SuccessfullyUpdated'));
                this.displayDialog = false;
                this.getFeedbacks();
            });
        } else {
            this._feedbackService.create(this.feedback).subscribe(() => {
                this.notify.success(this.l('SuccessfullyCreated'));
                this.displayDialog = false;
                this.getFeedbacks();
            });
        }
    }

    showEditDialog(record: any) {
        if (!this.permission.isGranted('Pages.Feedbacks.Edit')) {
            this.notify.error(this.l('YouIsNotAuthorized'));
            return;
        }
        if (record.creatorUserId !== this.appSession.userId && !this.permission.isGranted('Pages.Tenants')) {
            this.notify.warn(this.l('YouCanOnlyEditYourOwnFeedback'));
            return;
        }
        this.feedback = { ...record };
        this.uploadedFilePath = null;
        this.displayDialog = true;
    }

    delete(record: any) {
        if (!this.permission.isGranted('Pages.Feedbacks.Delete')) {
            this.notify.error(this.l('YouIsNotAuthorized'));
            return;
        }
        if (record.creatorUserId !== this.appSession.userId && !this.permission.isGranted('Pages.Tenants')) {
            this.notify.warn(this.l('YouCanOnlyDeleteYourOwnFeedback'));
            return;
        }
        abp.message.confirm(
            this.l('FeedbackDeleteWarningMessage', record.comment),
            undefined,
            (result: boolean) => {
                if (result) {
                    this._feedbackService.delete(record.id).subscribe(() => {
                        this.notify.success(this.l('SuccessfullyDeleted'));
                        this.getFeedbacks();
                    });
                }
            }
        );
    }

    getAttachmentUrl(path: string): string {
        if (!path) {
            return '';
        }
        if (path.startsWith('http')) {
            return path;
        }
        // Remove leading slash if present to avoid double slashes if base url has one
        if (path.startsWith('/')) {
            path = path.substring(1);
        }
        return AppConsts.remoteServiceBaseUrl + '/' + path;
    }

    canEditFeedback(record: any): boolean {
        if (!this.permission.isGranted('Pages.Feedbacks.Edit')) {
            return false;
        }
        // Admin can edit any feedback, users can only edit their own
        return record.creatorUserId === this.appSession.userId || this.permission.isGranted('Pages.Tenants');
    }

    canDeleteFeedback(record: any): boolean {
        if (!this.permission.isGranted('Pages.Feedbacks.Delete')) {
            return false;
        }
        // Admin can delete any feedback, users can only delete their own
        return record.creatorUserId === this.appSession.userId || this.permission.isGranted('Pages.Tenants');
    }
}
