import { Component, Injector, OnInit, ViewChild, AfterViewInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AppComponentBase } from '@shared/app-component-base';
import { CourseServiceProxy } from '@shared/services/course.service';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import { LazyLoadEvent, PrimeTemplate } from 'primeng/api';
import { Paginator } from 'primeng/paginator';
import { Table } from 'primeng/table';
import { finalize } from 'rxjs/operators';

import { SharedModule } from '@shared/shared.module';

@Component({
    standalone: true,
    imports: [SharedModule, CommonModule, PrimeTemplate],
    templateUrl: './courses.component.html',
    animations: [appModuleAnimation()]
})
export class CoursesComponent extends AppComponentBase implements OnInit, AfterViewInit {
    @ViewChild('dataTable', { static: true }) dataTable: Table;
    @ViewChild('paginator', { static: true }) paginator: Paginator;

    // Create/Edit Dialog
    displayDialog = false;
    course: any = {};
    isEdit = false;
    keyword = '';
    isActive: boolean | null = null;
    statusOptions = [
        { label: 'All', value: null },
        { label: 'Active', value: true },
        { label: 'Inactive', value: false }
    ];

    constructor(
        injector: Injector,
        private _courseService: CourseServiceProxy,
        private cd: ChangeDetectorRef
    ) {
        super(injector);
    }

    ngOnInit(): void {
        // Initial load is handled by onLazyLoad event from p-table
    }

    ngAfterViewInit(): void {
        // Force initial data load after view is initialized
        setTimeout(() => {
            this.getCourses();
        }, 100);
    }

    getCourses(event?: LazyLoadEvent) {
        if (event && this.primengTableHelper.shouldResetPaging(event)) {
            this.paginator.changePage(0);
        }

        console.log('getCourses called', event);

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

        if (this.isActive !== undefined && this.isActive !== null) {
            params.isActive = this.isActive;
        }

        this._courseService.getAll(params).pipe(finalize(() => this.primengTableHelper.hideLoadingIndicator())).subscribe({
            next: (result) => {
                console.log('API Response:', result);
                this.primengTableHelper.totalRecordsCount = result.result.totalCount;
                this.primengTableHelper.records = result.result.items;
                this.primengTableHelper.hideLoadingIndicator();
                this.cd.markForCheck(); // Trigger change detection in zoneless mode
            },
            error: (err) => {
                console.error('Error in getCourses:', err);
                this.primengTableHelper.hideLoadingIndicator();
                this.cd.markForCheck();
            }
        });
    }

    showCreateDialog() {
        if (!this.permission.isGranted('Pages.Courses.Create')) {
            this.notify.error(this.l('YouIsNotAuthorized'));
            return;
        }
        this.course = { isActive: true };
        this.isEdit = false;
        this.displayDialog = true;
    }

    showEditDialog(course: any) {
        if (!this.permission.isGranted('Pages.Courses.Edit')) {
            this.notify.error(this.l('YouIsNotAuthorized'));
            return;
        }
        this.course = { ...course }; // Clone
        this.isEdit = true;
        this.displayDialog = true;
    }

    saving = false;

    save() {
        this.saving = true;

        if (this.isEdit) {
            this._courseService.update(this.course)
                .pipe(finalize(() => { this.saving = false; this.cd.markForCheck(); }))
                .subscribe(() => {
                    this.notify.success(this.l('SuccessfullyUpdated'));
                    this.displayDialog = false;
                    this.getCourses();
                });
        } else {
            this._courseService.create(this.course)
                .pipe(finalize(() => { this.saving = false; this.cd.markForCheck(); }))
                .subscribe(() => {
                    this.notify.success(this.l('SuccessfullyCreated'));
                    this.displayDialog = false;
                    this.getCourses();
                });
        }
    }

    delete(course: any) {
        if (!this.permission.isGranted('Pages.Courses.Delete')) {
            this.notify.error(this.l('YouIsNotAuthorized'));
            return;
        }
        this.message.confirm(
            this.l('AreYouSureToDelete', course.courseName),
            this.l('AreYouSure'),
            (isConfirmed) => {
                if (isConfirmed) {
                    this._courseService.delete(course.id).subscribe(() => {
                        this.notify.success(this.l('SuccessfullyDeleted'));
                        this.getCourses();
                        this.cd.markForCheck();
                    });
                }
            }
        );
    }
}
