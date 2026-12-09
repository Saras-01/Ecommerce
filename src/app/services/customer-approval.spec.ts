import { TestBed } from '@angular/core/testing';
import { CustomerApproval } from './customer-approval';

describe('CustomerApproval', () => {
  let service: CustomerApproval;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(CustomerApproval);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
