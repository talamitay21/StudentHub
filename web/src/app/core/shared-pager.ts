/** Shared paging state used by the list screens */
export class PageState {
  page = 1;
  pageSize = 10;
  totalPages = 1;
  totalCount = 0;

  update(total: number, totalPages: number): void {
    this.totalCount = total;
    this.totalPages = Math.max(1, totalPages);
  }

  get canPrevious(): boolean {
    return this.page > 1;
  }

  get canNext(): boolean {
    return this.page < this.totalPages;
  }
}
