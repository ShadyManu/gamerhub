import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { catchError, map, Observable, of } from 'rxjs';
import { UserStore } from 'src/app/tabs/user/user.store';
import { environment } from 'src/environments/environment';
import { Result, ResultError } from 'src/shared/interfaces/backend.interfaces';

@Injectable({
  providedIn: 'root',
})
export class ApiUtilsService {
  private readonly http = inject(HttpClient);
  private readonly userStore = inject(UserStore);

  public query<T>(url: string, addApiPrefix = true): Observable<T | null> {
    return this.http
      .get<
        Result<T>
      >(`${environment.baseUrl}/${addApiPrefix ? 'api/' : ''}${url}`)
      .pipe(
        map((result) => {
          if (result.error) {
            this.handleError(result.error);
          }
          return result.data ?? null;
        }),
        catchError((error) => {
          const status = error.status;
          if (status === 429) {
            this.handleTooManyRequest();
          }
          return of();
        }),
      );
  }

  public request<T>(
    url: string,
    body: any,
    addApiPrefix = true,
  ): Observable<T | null> {
    return this.http
      .post<
        Result<T>
      >(`${environment.baseUrl}/${addApiPrefix ? 'api/' : ''}${url}`, body)
      .pipe(
        map((result) => {
          if (result.error) {
            this.handleError(result.error);
          }
          return result.data ?? null;
        }),
        catchError((error) => {
          const status = error.status;
          if (status === 429) {
            this.handleTooManyRequest();
          }
          return of();
        }),
      );
  }

  public delete<T>(url: string, addApiPrefix = true): Observable<T | null> {
    return this.http
      .delete<
        Result<T>
      >(`${environment.baseUrl}/${addApiPrefix ? 'api/' : ''}${url}`)
      .pipe(
        map((result) => {
          if (result.error) {
            this.handleError(result.error);
          }
          return result.data ?? null;
        }),
        catchError((error) => {
          const status = error.status;
          if (status === 429) {
            this.handleTooManyRequest();
          }
          return of();
        }),
      );
  }

  public patch<T>(
    url: string,
    body?: any,
    addApiPrefix = true,
  ): Observable<T | null> {
    return this.http
      .patch<
        Result<T>
      >(`${environment.baseUrl}/${addApiPrefix ? 'api/' : ''}${url}`, body)
      .pipe(
        map((result) => {
          if (result.error) {
            this.handleError(result.error);
          }
          return result.data ?? null;
        }),
        catchError((error) => {
          const status = error.status;
          if (status === 429) {
            this.handleTooManyRequest();
          }
          return of();
        }),
      );
  }

  private handleTooManyRequest() {
    const error = {
      message: 'Too many requests. Please try again later.',
      innerException: null,
    };
    this.handleError(error);
  }

  private handleError(error: ResultError): void {
    let errorMessage = error.message;
    if (error.innerException) {
      errorMessage += `\n${error.innerException}`;
    }
    this.userStore.setErrorMessage(errorMessage);
  }
}
