export interface GetParameterResponse {
  id: string;
  name: string;
  type: string;
  instance: string;
  [key: string]: unknown;
}
