export interface GetVariableResponse {
  id: string;
  name: string;
  type: string;
  instance: string;
  [key: string]: unknown;
}
