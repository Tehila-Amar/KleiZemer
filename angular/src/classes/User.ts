export class User {
    constructor(
    public id: number,
    public fullName: string,
    public email: string,
    public passwordHash: string,
    public isAdmin: boolean){}
  }